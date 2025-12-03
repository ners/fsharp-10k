namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo784 = Foo of Foo783 | Bar

[<RequireQualifiedAccess>]
module Foo784 =
    let foo: Foo784 = Foo784.Foo Foo783.foo
