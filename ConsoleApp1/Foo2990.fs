namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2990 =
    | Foo of Foo2989
    | Bar

[<RequireQualifiedAccess>]
module Foo2990 =
    let foo: Foo2990 = Foo2990.Foo Foo2989.foo

    let tryGetFoo (foo: Foo2990) : Foo2989 option =
        match foo with
        | Foo2990.Foo foo -> Some foo
        | Foo2990.Bar -> None
