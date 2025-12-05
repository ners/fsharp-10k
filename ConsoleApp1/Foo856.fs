namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo856 =
    | Foo of Foo855
    | Bar

[<RequireQualifiedAccess>]
module Foo856 =
    let foo: Foo856 = Foo856.Foo Foo855.foo

    let tryGetFoo (foo: Foo856) : Foo855 option =
        match foo with
        | Foo856.Foo foo -> Some foo
        | Foo856.Bar -> None
