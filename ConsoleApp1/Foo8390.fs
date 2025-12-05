namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8390 =
    | Foo of Foo8389
    | Bar

[<RequireQualifiedAccess>]
module Foo8390 =
    let foo: Foo8390 = Foo8390.Foo Foo8389.foo

    let tryGetFoo (foo: Foo8390) : Foo8389 option =
        match foo with
        | Foo8390.Foo foo -> Some foo
        | Foo8390.Bar -> None
