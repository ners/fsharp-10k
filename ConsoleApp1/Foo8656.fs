namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8656 =
    | Foo of Foo8655
    | Bar

[<RequireQualifiedAccess>]
module Foo8656 =
    let foo: Foo8656 = Foo8656.Foo Foo8655.foo

    let tryGetFoo (foo: Foo8656) : Foo8655 option =
        match foo with
        | Foo8656.Foo foo -> Some foo
        | Foo8656.Bar -> None
