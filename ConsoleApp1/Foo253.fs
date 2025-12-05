namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo253 =
    | Foo of Foo252
    | Bar

[<RequireQualifiedAccess>]
module Foo253 =
    let foo: Foo253 = Foo253.Foo Foo252.foo

    let tryGetFoo (foo: Foo253) : Foo252 option =
        match foo with
        | Foo253.Foo foo -> Some foo
        | Foo253.Bar -> None
