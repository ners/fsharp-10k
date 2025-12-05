namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo746 =
    | Foo of Foo745
    | Bar

[<RequireQualifiedAccess>]
module Foo746 =
    let foo: Foo746 = Foo746.Foo Foo745.foo

    let tryGetFoo (foo: Foo746) : Foo745 option =
        match foo with
        | Foo746.Foo foo -> Some foo
        | Foo746.Bar -> None
