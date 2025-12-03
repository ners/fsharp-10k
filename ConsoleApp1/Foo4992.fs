namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4992 = Foo of Foo4991 | Bar

[<RequireQualifiedAccess>]
module Foo4992 =
    let foo: Foo4992 = Foo4992.Foo Foo4991.foo
