namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8857 =
    | Foo of Foo8856
    | Bar

[<RequireQualifiedAccess>]
module Foo8857 =
    let foo: Foo8857 = Foo8857.Foo Foo8856.foo

    let tryGetFoo (foo: Foo8857) : Foo8856 option =
        match foo with
        | Foo8857.Foo foo -> Some foo
        | Foo8857.Bar -> None
