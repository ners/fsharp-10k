namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9933 =
    | Foo of Foo9932
    | Bar

[<RequireQualifiedAccess>]
module Foo9933 =
    let foo: Foo9933 = Foo9933.Foo Foo9932.foo

    let tryGetFoo (foo: Foo9933) : Foo9932 option =
        match foo with
        | Foo9933.Foo foo -> Some foo
        | Foo9933.Bar -> None
