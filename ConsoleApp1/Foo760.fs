namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo760 = Foo of Foo759 | Bar

[<RequireQualifiedAccess>]
module Foo760 =
    let foo: Foo760 = Foo760.Foo Foo759.foo
