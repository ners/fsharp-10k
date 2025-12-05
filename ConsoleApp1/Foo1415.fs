namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1415 =
    | Foo of Foo1414
    | Bar

[<RequireQualifiedAccess>]
module Foo1415 =
    let foo: Foo1415 = Foo1415.Foo Foo1414.foo

    let tryGetFoo (foo: Foo1415) : Foo1414 option =
        match foo with
        | Foo1415.Foo foo -> Some foo
        | Foo1415.Bar -> None
