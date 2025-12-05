namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8905 =
    | Foo of Foo8904
    | Bar

[<RequireQualifiedAccess>]
module Foo8905 =
    let foo: Foo8905 = Foo8905.Foo Foo8904.foo

    let tryGetFoo (foo: Foo8905) : Foo8904 option =
        match foo with
        | Foo8905.Foo foo -> Some foo
        | Foo8905.Bar -> None
