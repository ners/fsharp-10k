namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8008 =
    | Foo of Foo8007
    | Bar

[<RequireQualifiedAccess>]
module Foo8008 =
    let foo: Foo8008 = Foo8008.Foo Foo8007.foo

    let tryGetFoo (foo: Foo8008) : Foo8007 option =
        match foo with
        | Foo8008.Foo foo -> Some foo
        | Foo8008.Bar -> None
