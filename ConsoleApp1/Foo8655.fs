namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8655 =
    | Foo of Foo8654
    | Bar

[<RequireQualifiedAccess>]
module Foo8655 =
    let foo: Foo8655 = Foo8655.Foo Foo8654.foo

    let tryGetFoo (foo: Foo8655) : Foo8654 option =
        match foo with
        | Foo8655.Foo foo -> Some foo
        | Foo8655.Bar -> None
