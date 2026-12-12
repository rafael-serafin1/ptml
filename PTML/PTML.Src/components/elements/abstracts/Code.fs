namespace PTML
open PTML.DOM

module Code =
    type ExecMethod = API.ExecutionMethod

    let getExecutionMethod(code: string): ExecMethod =
        API.parseExecutionMethod code