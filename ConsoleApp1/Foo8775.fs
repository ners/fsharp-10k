namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8775 =
    | Foo of Foo8774
    | Bar

[<RequireQualifiedAccess>]
module Foo8775 =
    let foo: Foo8775 = Foo8775.Foo Foo8774.foo

    let tryGetFoo (foo: Foo8775) : Foo8774 option =
        match foo with
        | Foo8775.Foo foo -> Some foo
        | Foo8775.Bar -> None
