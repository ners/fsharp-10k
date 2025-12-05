namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8860 =
    | Foo of Foo8859
    | Bar

[<RequireQualifiedAccess>]
module Foo8860 =
    let foo: Foo8860 = Foo8860.Foo Foo8859.foo

    let tryGetFoo (foo: Foo8860) : Foo8859 option =
        match foo with
        | Foo8860.Foo foo -> Some foo
        | Foo8860.Bar -> None
