namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8739 =
    | Foo of Foo8738
    | Bar

[<RequireQualifiedAccess>]
module Foo8739 =
    let foo: Foo8739 = Foo8739.Foo Foo8738.foo

    let tryGetFoo (foo: Foo8739) : Foo8738 option =
        match foo with
        | Foo8739.Foo foo -> Some foo
        | Foo8739.Bar -> None
