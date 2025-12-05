namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8912 =
    | Foo of Foo8911
    | Bar

[<RequireQualifiedAccess>]
module Foo8912 =
    let foo: Foo8912 = Foo8912.Foo Foo8911.foo

    let tryGetFoo (foo: Foo8912) : Foo8911 option =
        match foo with
        | Foo8912.Foo foo -> Some foo
        | Foo8912.Bar -> None
