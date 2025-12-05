namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1358 =
    | Foo of Foo1357
    | Bar

[<RequireQualifiedAccess>]
module Foo1358 =
    let foo: Foo1358 = Foo1358.Foo Foo1357.foo

    let tryGetFoo (foo: Foo1358) : Foo1357 option =
        match foo with
        | Foo1358.Foo foo -> Some foo
        | Foo1358.Bar -> None
