namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7141 =
    | Foo of Foo7140
    | Bar

[<RequireQualifiedAccess>]
module Foo7141 =
    let foo: Foo7141 = Foo7141.Foo Foo7140.foo

    let tryGetFoo (foo: Foo7141) : Foo7140 option =
        match foo with
        | Foo7141.Foo foo -> Some foo
        | Foo7141.Bar -> None
