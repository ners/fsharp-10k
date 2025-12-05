namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo900 =
    | Foo of Foo899
    | Bar

[<RequireQualifiedAccess>]
module Foo900 =
    let foo: Foo900 = Foo900.Foo Foo899.foo

    let tryGetFoo (foo: Foo900) : Foo899 option =
        match foo with
        | Foo900.Foo foo -> Some foo
        | Foo900.Bar -> None
