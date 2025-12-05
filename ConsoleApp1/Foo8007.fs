namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8007 =
    | Foo of Foo8006
    | Bar

[<RequireQualifiedAccess>]
module Foo8007 =
    let foo: Foo8007 = Foo8007.Foo Foo8006.foo

    let tryGetFoo (foo: Foo8007) : Foo8006 option =
        match foo with
        | Foo8007.Foo foo -> Some foo
        | Foo8007.Bar -> None
