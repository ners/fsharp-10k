namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8647 =
    | Foo of Foo8646
    | Bar

[<RequireQualifiedAccess>]
module Foo8647 =
    let foo: Foo8647 = Foo8647.Foo Foo8646.foo

    let tryGetFoo (foo: Foo8647) : Foo8646 option =
        match foo with
        | Foo8647.Foo foo -> Some foo
        | Foo8647.Bar -> None
