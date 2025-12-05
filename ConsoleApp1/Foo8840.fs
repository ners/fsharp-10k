namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8840 =
    | Foo of Foo8839
    | Bar

[<RequireQualifiedAccess>]
module Foo8840 =
    let foo: Foo8840 = Foo8840.Foo Foo8839.foo

    let tryGetFoo (foo: Foo8840) : Foo8839 option =
        match foo with
        | Foo8840.Foo foo -> Some foo
        | Foo8840.Bar -> None
