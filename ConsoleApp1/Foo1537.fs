namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1537 =
    | Foo of Foo1536
    | Bar

[<RequireQualifiedAccess>]
module Foo1537 =
    let foo: Foo1537 = Foo1537.Foo Foo1536.foo

    let tryGetFoo (foo: Foo1537) : Foo1536 option =
        match foo with
        | Foo1537.Foo foo -> Some foo
        | Foo1537.Bar -> None
