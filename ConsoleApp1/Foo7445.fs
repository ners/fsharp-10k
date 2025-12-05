namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7445 =
    | Foo of Foo7444
    | Bar

[<RequireQualifiedAccess>]
module Foo7445 =
    let foo: Foo7445 = Foo7445.Foo Foo7444.foo

    let tryGetFoo (foo: Foo7445) : Foo7444 option =
        match foo with
        | Foo7445.Foo foo -> Some foo
        | Foo7445.Bar -> None
