namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4638 = Foo of Foo4637 | Bar

[<RequireQualifiedAccess>]
module Foo4638 =
    let foo: Foo4638 = Foo4638.Foo Foo4637.foo
