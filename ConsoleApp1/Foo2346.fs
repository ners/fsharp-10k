namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2346 =
    | Foo of Foo2345
    | Bar

[<RequireQualifiedAccess>]
module Foo2346 =
    let foo: Foo2346 = Foo2346.Foo Foo2345.foo

    let tryGetFoo (foo: Foo2346) : Foo2345 option =
        match foo with
        | Foo2346.Foo foo -> Some foo
        | Foo2346.Bar -> None
