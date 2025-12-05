namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4903 =
    | Foo of Foo4902
    | Bar

[<RequireQualifiedAccess>]
module Foo4903 =
    let foo: Foo4903 = Foo4903.Foo Foo4902.foo

    let tryGetFoo (foo: Foo4903) : Foo4902 option =
        match foo with
        | Foo4903.Foo foo -> Some foo
        | Foo4903.Bar -> None
