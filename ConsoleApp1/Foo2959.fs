namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2959 =
    | Foo of Foo2958
    | Bar

[<RequireQualifiedAccess>]
module Foo2959 =
    let foo: Foo2959 = Foo2959.Foo Foo2958.foo

    let tryGetFoo (foo: Foo2959) : Foo2958 option =
        match foo with
        | Foo2959.Foo foo -> Some foo
        | Foo2959.Bar -> None
