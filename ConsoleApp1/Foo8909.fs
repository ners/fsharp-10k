namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8909 =
    | Foo of Foo8908
    | Bar

[<RequireQualifiedAccess>]
module Foo8909 =
    let foo: Foo8909 = Foo8909.Foo Foo8908.foo

    let tryGetFoo (foo: Foo8909) : Foo8908 option =
        match foo with
        | Foo8909.Foo foo -> Some foo
        | Foo8909.Bar -> None
