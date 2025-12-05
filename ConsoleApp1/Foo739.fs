namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo739 =
    | Foo of Foo738
    | Bar

[<RequireQualifiedAccess>]
module Foo739 =
    let foo: Foo739 = Foo739.Foo Foo738.foo

    let tryGetFoo (foo: Foo739) : Foo738 option =
        match foo with
        | Foo739.Foo foo -> Some foo
        | Foo739.Bar -> None
