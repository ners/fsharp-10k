namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2029 =
    | Foo of Foo2028
    | Bar

[<RequireQualifiedAccess>]
module Foo2029 =
    let foo: Foo2029 = Foo2029.Foo Foo2028.foo

    let tryGetFoo (foo: Foo2029) : Foo2028 option =
        match foo with
        | Foo2029.Foo foo -> Some foo
        | Foo2029.Bar -> None
