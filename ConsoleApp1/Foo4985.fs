namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4985 = Foo of Foo4984 | Bar

[<RequireQualifiedAccess>]
module Foo4985 =
    let foo: Foo4985 = Foo4985.Foo Foo4984.foo
