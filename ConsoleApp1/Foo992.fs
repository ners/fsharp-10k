namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo992 = Foo of Foo991 | Bar

[<RequireQualifiedAccess>]
module Foo992 =
    let foo: Foo992 = Foo992.Foo Foo991.foo
