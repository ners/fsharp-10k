namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2149 =
    | Foo of Foo2148
    | Bar

[<RequireQualifiedAccess>]
module Foo2149 =
    let foo: Foo2149 = Foo2149.Foo Foo2148.foo

    let tryGetFoo (foo: Foo2149) : Foo2148 option =
        match foo with
        | Foo2149.Foo foo -> Some foo
        | Foo2149.Bar -> None
