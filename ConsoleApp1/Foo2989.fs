namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2989 =
    | Foo of Foo2988
    | Bar

[<RequireQualifiedAccess>]
module Foo2989 =
    let foo: Foo2989 = Foo2989.Foo Foo2988.foo

    let tryGetFoo (foo: Foo2989) : Foo2988 option =
        match foo with
        | Foo2989.Foo foo -> Some foo
        | Foo2989.Bar -> None
