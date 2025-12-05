namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5746 =
    | Foo of Foo5745
    | Bar

[<RequireQualifiedAccess>]
module Foo5746 =
    let foo: Foo5746 = Foo5746.Foo Foo5745.foo

    let tryGetFoo (foo: Foo5746) : Foo5745 option =
        match foo with
        | Foo5746.Foo foo -> Some foo
        | Foo5746.Bar -> None
