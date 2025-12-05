namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1357 =
    | Foo of Foo1356
    | Bar

[<RequireQualifiedAccess>]
module Foo1357 =
    let foo: Foo1357 = Foo1357.Foo Foo1356.foo

    let tryGetFoo (foo: Foo1357) : Foo1356 option =
        match foo with
        | Foo1357.Foo foo -> Some foo
        | Foo1357.Bar -> None
