namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4903 = Foo of Foo4902 | Bar

[<RequireQualifiedAccess>]
module Foo4903 =
    let foo: Foo4903 = Foo4903.Foo Foo4902.foo
