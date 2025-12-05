namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8000 =
    | Foo of Foo7999
    | Bar

[<RequireQualifiedAccess>]
module Foo8000 =
    let foo: Foo8000 = Foo8000.Foo Foo7999.foo

    let tryGetFoo (foo: Foo8000) : Foo7999 option =
        match foo with
        | Foo8000.Foo foo -> Some foo
        | Foo8000.Bar -> None
