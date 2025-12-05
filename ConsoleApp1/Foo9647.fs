namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9647 =
    | Foo of Foo9646
    | Bar

[<RequireQualifiedAccess>]
module Foo9647 =
    let foo: Foo9647 = Foo9647.Foo Foo9646.foo

    let tryGetFoo (foo: Foo9647) : Foo9646 option =
        match foo with
        | Foo9647.Foo foo -> Some foo
        | Foo9647.Bar -> None
