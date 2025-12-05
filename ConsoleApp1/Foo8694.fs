namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8694 =
    | Foo of Foo8693
    | Bar

[<RequireQualifiedAccess>]
module Foo8694 =
    let foo: Foo8694 = Foo8694.Foo Foo8693.foo

    let tryGetFoo (foo: Foo8694) : Foo8693 option =
        match foo with
        | Foo8694.Foo foo -> Some foo
        | Foo8694.Bar -> None
