namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3933 =
    | Foo of Foo3932
    | Bar

[<RequireQualifiedAccess>]
module Foo3933 =
    let foo: Foo3933 = Foo3933.Foo Foo3932.foo

    let tryGetFoo (foo: Foo3933) : Foo3932 option =
        match foo with
        | Foo3933.Foo foo -> Some foo
        | Foo3933.Bar -> None
