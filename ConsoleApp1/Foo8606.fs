namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8606 =
    | Foo of Foo8605
    | Bar

[<RequireQualifiedAccess>]
module Foo8606 =
    let foo: Foo8606 = Foo8606.Foo Foo8605.foo

    let tryGetFoo (foo: Foo8606) : Foo8605 option =
        match foo with
        | Foo8606.Foo foo -> Some foo
        | Foo8606.Bar -> None
