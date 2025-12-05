namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8944 =
    | Foo of Foo8943
    | Bar

[<RequireQualifiedAccess>]
module Foo8944 =
    let foo: Foo8944 = Foo8944.Foo Foo8943.foo

    let tryGetFoo (foo: Foo8944) : Foo8943 option =
        match foo with
        | Foo8944.Foo foo -> Some foo
        | Foo8944.Bar -> None
