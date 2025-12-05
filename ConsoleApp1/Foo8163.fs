namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8163 =
    | Foo of Foo8162
    | Bar

[<RequireQualifiedAccess>]
module Foo8163 =
    let foo: Foo8163 = Foo8163.Foo Foo8162.foo

    let tryGetFoo (foo: Foo8163) : Foo8162 option =
        match foo with
        | Foo8163.Foo foo -> Some foo
        | Foo8163.Bar -> None
