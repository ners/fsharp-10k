namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8205 =
    | Foo of Foo8204
    | Bar

[<RequireQualifiedAccess>]
module Foo8205 =
    let foo: Foo8205 = Foo8205.Foo Foo8204.foo

    let tryGetFoo (foo: Foo8205) : Foo8204 option =
        match foo with
        | Foo8205.Foo foo -> Some foo
        | Foo8205.Bar -> None
