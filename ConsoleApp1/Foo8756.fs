namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8756 =
    | Foo of Foo8755
    | Bar

[<RequireQualifiedAccess>]
module Foo8756 =
    let foo: Foo8756 = Foo8756.Foo Foo8755.foo

    let tryGetFoo (foo: Foo8756) : Foo8755 option =
        match foo with
        | Foo8756.Foo foo -> Some foo
        | Foo8756.Bar -> None
