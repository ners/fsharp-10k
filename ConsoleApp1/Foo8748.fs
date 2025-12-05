namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8748 =
    | Foo of Foo8747
    | Bar

[<RequireQualifiedAccess>]
module Foo8748 =
    let foo: Foo8748 = Foo8748.Foo Foo8747.foo

    let tryGetFoo (foo: Foo8748) : Foo8747 option =
        match foo with
        | Foo8748.Foo foo -> Some foo
        | Foo8748.Bar -> None
