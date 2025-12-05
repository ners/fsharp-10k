namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8832 =
    | Foo of Foo8831
    | Bar

[<RequireQualifiedAccess>]
module Foo8832 =
    let foo: Foo8832 = Foo8832.Foo Foo8831.foo

    let tryGetFoo (foo: Foo8832) : Foo8831 option =
        match foo with
        | Foo8832.Foo foo -> Some foo
        | Foo8832.Bar -> None
