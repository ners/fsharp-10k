namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8749 =
    | Foo of Foo8748
    | Bar

[<RequireQualifiedAccess>]
module Foo8749 =
    let foo: Foo8749 = Foo8749.Foo Foo8748.foo

    let tryGetFoo (foo: Foo8749) : Foo8748 option =
        match foo with
        | Foo8749.Foo foo -> Some foo
        | Foo8749.Bar -> None
