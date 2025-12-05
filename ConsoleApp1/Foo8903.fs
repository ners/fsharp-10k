namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8903 =
    | Foo of Foo8902
    | Bar

[<RequireQualifiedAccess>]
module Foo8903 =
    let foo: Foo8903 = Foo8903.Foo Foo8902.foo

    let tryGetFoo (foo: Foo8903) : Foo8902 option =
        match foo with
        | Foo8903.Foo foo -> Some foo
        | Foo8903.Bar -> None
