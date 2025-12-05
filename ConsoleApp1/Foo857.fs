namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo857 =
    | Foo of Foo856
    | Bar

[<RequireQualifiedAccess>]
module Foo857 =
    let foo: Foo857 = Foo857.Foo Foo856.foo

    let tryGetFoo (foo: Foo857) : Foo856 option =
        match foo with
        | Foo857.Foo foo -> Some foo
        | Foo857.Bar -> None
