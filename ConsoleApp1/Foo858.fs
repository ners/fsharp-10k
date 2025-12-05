namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo858 =
    | Foo of Foo857
    | Bar

[<RequireQualifiedAccess>]
module Foo858 =
    let foo: Foo858 = Foo858.Foo Foo857.foo

    let tryGetFoo (foo: Foo858) : Foo857 option =
        match foo with
        | Foo858.Foo foo -> Some foo
        | Foo858.Bar -> None
