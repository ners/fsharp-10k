namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8029 =
    | Foo of Foo8028
    | Bar

[<RequireQualifiedAccess>]
module Foo8029 =
    let foo: Foo8029 = Foo8029.Foo Foo8028.foo

    let tryGetFoo (foo: Foo8029) : Foo8028 option =
        match foo with
        | Foo8029.Foo foo -> Some foo
        | Foo8029.Bar -> None
