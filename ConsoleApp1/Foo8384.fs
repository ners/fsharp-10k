namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8384 =
    | Foo of Foo8383
    | Bar

[<RequireQualifiedAccess>]
module Foo8384 =
    let foo: Foo8384 = Foo8384.Foo Foo8383.foo

    let tryGetFoo (foo: Foo8384) : Foo8383 option =
        match foo with
        | Foo8384.Foo foo -> Some foo
        | Foo8384.Bar -> None
