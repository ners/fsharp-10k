namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo682 = Foo of Foo681 | Bar

[<RequireQualifiedAccess>]
module Foo682 =
    let foo: Foo682 = Foo682.Foo Foo681.foo
