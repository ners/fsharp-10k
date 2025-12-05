namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2614 =
    | Foo of Foo2613
    | Bar

[<RequireQualifiedAccess>]
module Foo2614 =
    let foo: Foo2614 = Foo2614.Foo Foo2613.foo

    let tryGetFoo (foo: Foo2614) : Foo2613 option =
        match foo with
        | Foo2614.Foo foo -> Some foo
        | Foo2614.Bar -> None
